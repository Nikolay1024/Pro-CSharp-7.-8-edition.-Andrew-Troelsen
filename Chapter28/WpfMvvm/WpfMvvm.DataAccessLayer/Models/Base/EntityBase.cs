using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WpfMvvm.DataAccessLayer.Models.Base
{
    public class EntityBase : INotifyDataErrorInfo, INotifyPropertyChanged
    {
        [Key]
        public int Id { get; set; }

        [Timestamp]
        public byte[] Timestamp { get; set; }

        [NotMapped]
        public bool IsChanged { get; set; }
        protected readonly Dictionary<string, List<string>> errors = new Dictionary<string, List<string>>();
        public bool HasErrors => errors.Count != 0;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return errors.Values;
            else if (errors.ContainsKey(propertyName))
                return errors[propertyName];
            else
                return null;
        }
        protected string[] GetErrorsFromAnnotations<T>(string propertyName, T value)
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(this, null, null) { MemberName = propertyName };
            bool isValid = Validator.TryValidateProperty(value, validationContext, validationResults);
            string[] errors = isValid ? null : Array.ConvertAll(validationResults.ToArray(), vr => vr.ErrorMessage);
            return errors;
        }

        protected void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
        protected void AddError(string propertyName, string error)
        {
            AddErrors(propertyName, new List<string>() { error });
        }
        protected void AddErrors(string propertyName, IList<string> errors)
        {
            if (errors == null || errors.Count == 0)
                return;

            bool changed = false;
            if (!this.errors.ContainsKey(propertyName))
            {
                this.errors.Add(propertyName, new List<string>());
                changed = true;
            }
            foreach (string error in errors)
            {
                if (this.errors[propertyName].Contains(error))
                    continue;
                this.errors[propertyName].Add(error);
                changed = true;
            }
            if (changed)
                OnErrorsChanged(propertyName);
        }
        protected void ClearErrors(string propertyName = "")
        {
            if (string.IsNullOrEmpty(propertyName))
                errors.Clear();
            else
                errors.Remove(propertyName);

            OnErrorsChanged(propertyName);
        }
    }
}
