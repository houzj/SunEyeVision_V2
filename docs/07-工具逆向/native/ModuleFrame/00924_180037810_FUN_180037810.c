
facet * FUN_180037810(locale *param_1)

{
  longlong lVar1;
  __uint64 _Var2;
  _Locimp *p_Var3;
  facet *pfVar4;
  _Lockit local_res8 [8];
  facet *local_res10;
  bad_cast local_20 [24];
  
  std::_Lockit::_Lockit(local_res8,0);
  local_res10 = DAT_1802b2278;
  _Var2 = std::locale::id::operator_unsigned___int64((id *)id_exref);
  lVar1 = *(longlong *)param_1;
  if (_Var2 < *(ulonglong *)(lVar1 + 0x18)) {
    pfVar4 = *(facet **)(*(longlong *)(lVar1 + 0x10) + _Var2 * 8);
    if (pfVar4 != (facet *)0x0) goto LAB_1800378f3;
  }
  else {
    pfVar4 = (facet *)0x0;
  }
  if (*(char *)(lVar1 + 0x24) == '\0') {
LAB_18003788e:
    if (pfVar4 != (facet *)0x0) goto LAB_1800378f3;
  }
  else {
    p_Var3 = std::locale::_Getgloballocale();
    if (_Var2 < *(ulonglong *)(p_Var3 + 0x18)) {
      pfVar4 = *(facet **)(*(longlong *)(p_Var3 + 0x10) + _Var2 * 8);
      goto LAB_18003788e;
    }
  }
  pfVar4 = local_res10;
  if (local_res10 == (facet *)0x0) {
    _Var2 = std::codecvt<char,char,int>::_Getcat(&local_res10,param_1);
    pfVar4 = local_res10;
    if (_Var2 == 0xffffffffffffffff) {
      std::bad_cast::bad_cast(local_20,"bad cast");
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_20,(ThrowInfo *)&DAT_1802a02e8);
    }
    DAT_1802b2278 = local_res10;
    (**(code **)(*(longlong *)local_res10 + 8))(local_res10);
    Facet_Register(pfVar4);
  }
LAB_1800378f3:
  std::_Lockit::~_Lockit(local_res8);
  return pfVar4;
}

