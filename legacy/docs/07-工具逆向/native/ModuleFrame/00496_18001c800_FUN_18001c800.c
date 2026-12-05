
longlong * FUN_18001c800(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  __uint64 _Var2;
  _Locimp *p_Var3;
  longlong lVar4;
  longlong *plVar5;
  _Lockit local_res8 [8];
  longlong *local_res10;
  undefined8 uVar6;
  bad_cast local_30 [24];
  
  uVar6 = 0xfffffffffffffffe;
  std::_Lockit::_Lockit(local_res8,0);
  plVar1 = DAT_1802b2220;
  local_res10 = DAT_1802b2220;
  _Var2 = std::locale::id::operator_unsigned___int64((id *)id_exref);
  lVar4 = *param_1;
  if (_Var2 < *(ulonglong *)(lVar4 + 0x18)) {
    plVar5 = *(longlong **)(*(longlong *)(lVar4 + 0x10) + _Var2 * 8);
    if (plVar5 != (longlong *)0x0) goto LAB_18001c8e0;
  }
  else {
    plVar5 = (longlong *)0x0;
  }
  if (*(char *)(lVar4 + 0x24) == '\0') {
LAB_18001c87c:
    if (plVar5 != (longlong *)0x0) goto LAB_18001c8e0;
  }
  else {
    p_Var3 = std::locale::_Getgloballocale();
    if (_Var2 < *(ulonglong *)(p_Var3 + 0x18)) {
      plVar5 = *(longlong **)(*(longlong *)(p_Var3 + 0x10) + _Var2 * 8);
      goto LAB_18001c87c;
    }
  }
  plVar5 = plVar1;
  if (plVar1 == (longlong *)0x0) {
    lVar4 = FUN_18001c720(&local_res10,param_1,param_3,param_4,uVar6);
    plVar5 = local_res10;
    if (lVar4 == -1) {
      std::bad_cast::bad_cast(local_30,"bad cast");
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_30,(ThrowInfo *)&DAT_1802a02e8);
    }
    DAT_1802b2220 = local_res10;
    (**(code **)(*local_res10 + 8))(local_res10);
    Facet_Register(plVar5);
  }
LAB_18001c8e0:
  std::_Lockit::~_Lockit(local_res8);
  return plVar5;
}

