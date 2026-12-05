
void FUN_1801507b0(longlong param_1,facet *param_2)

{
  undefined4 uVar1;
  _Locimp *this;
  __uint64 _Var2;
  undefined8 *puVar3;
  
  uVar1 = DAT_1802b4604;
  *(facet **)(param_1 + 8) = param_2;
  *(undefined4 *)(param_1 + 0x58) = uVar1;
  this = std::locale::_Locimp::_New_Locimp(*(_Locimp **)(param_1 + 0x10));
  if (param_2 != (facet *)0x0) {
    _Var2 = std::locale::id::operator_unsigned___int64((id *)id_exref);
    std::locale::_Locimp::_Addfac(this,param_2,_Var2);
    _Var2 = std::codecvt<wchar_t,char,int>::_Getcat((facet **)0x0,(locale *)0x0);
    if (_Var2 != 0xffffffffffffffff) {
      *(undefined4 *)(this + 0x20) = 0;
      std::_Yarn<char>::operator=((_Yarn<char> *)(this + 0x28),"*");
    }
  }
  if (*(_Locimp **)(param_1 + 0x10) != this) {
    puVar3 = (undefined8 *)(**(code **)(*(longlong *)*(_Locimp **)(param_1 + 0x10) + 0x10))();
    if (puVar3 != (undefined8 *)0x0) {
      (**(code **)*puVar3)(puVar3,1);
    }
    *(_Locimp **)(param_1 + 0x10) = this;
    (**(code **)(*(longlong *)this + 8))(this);
  }
  if (this != (_Locimp *)0x0) {
    puVar3 = (undefined8 *)(**(code **)(*(longlong *)this + 0x10))(this);
    if (puVar3 != (undefined8 *)0x0) {
      (**(code **)*puVar3)(puVar3,1);
    }
  }
  *(undefined8 *)(param_1 + 0x60) = 0;
  return;
}

