using UnityEngine;

public interface ISpecification<in T>
{
    string ErrorMessage { get; }
    bool IsSatisfiedBy(T t);

}
