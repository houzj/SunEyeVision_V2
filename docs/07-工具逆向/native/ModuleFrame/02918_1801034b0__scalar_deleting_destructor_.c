
/* Library Function - Single Match
    public: virtual void * __ptr64 __cdecl std::bad_alloc::`scalar deleting destructor'(unsigned
   int) __ptr64
   
   Libraries: Visual Studio 2012 Release, Visual Studio 2015 Release */

void * __thiscall std::bad_alloc::_scalar_deleting_destructor_(bad_alloc *this,uint param_1)

{
  *(undefined ***)this = tinyxml2::XMLDeclaration::vftable;
  FUN_180102990();
  if ((param_1 & 1) != 0) {
    operator_delete(this);
  }
  return this;
}

