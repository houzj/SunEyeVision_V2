
void FUN_1800c9ad0(longlong param_1)

{
  int iVar1;
  longlong *plVar2;
  
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar1 = _Mtx_lock(&DAT_1802b29a8);
  plVar2 = DAT_1802b2990;
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
    plVar2 = DAT_1802b2990;
  }
  do {
    if (plVar2 == DAT_1802b2998) {
LAB_1800c9b5c:
      iVar1 = _Mtx_unlock(&DAT_1802b29a8);
      if (iVar1 != 0) {
        std::_Throw_C_error(iVar1);
      }
      plVar2 = (longlong *)(param_1 + 0x98);
      FUN_1800d0000(plVar2,*(undefined8 *)(*plVar2 + 8));
      *(longlong *)(*plVar2 + 8) = *plVar2;
      *(longlong *)*plVar2 = *plVar2;
      *(longlong *)(*plVar2 + 0x10) = *plVar2;
      *(undefined8 *)(param_1 + 0xa0) = 0;
      return;
    }
    if (*plVar2 == param_1) {
      memmove(plVar2,plVar2 + 1,
              (longlong)DAT_1802b2998 - (longlong)(plVar2 + 1) & 0xfffffffffffffff8);
      DAT_1802b2998 = DAT_1802b2998 + -1;
      goto LAB_1800c9b5c;
    }
    plVar2 = plVar2 + 1;
  } while( true );
}

