
undefined8 * FUN_180031a70(longlong param_1,undefined8 *param_2,longlong param_3,int param_4)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  fpos_t local_res8;
  
  if (((**(longlong **)(param_1 + 0x38) == param_1 + 0x80) && (param_4 == 1)) &&
     (*(longlong *)(param_1 + 0x78) == 0)) {
    param_3 = param_3 + -1;
  }
  if (*(longlong *)(param_1 + 0x90) != 0) {
    cVar1 = FUN_180034e30();
    if (cVar1 != '\0') {
      if ((param_3 != 0) || (param_4 != 1)) {
        iVar2 = _fseeki64(*(FILE **)(param_1 + 0x90),param_3,param_4);
        if (iVar2 != 0) goto LAB_180031b18;
      }
      iVar2 = fgetpos(*(FILE **)(param_1 + 0x90),&local_res8);
      if (iVar2 == 0) {
        FUN_180035060(param_1);
        *param_2 = 0;
        param_2[1] = local_res8;
        uVar3 = *(undefined4 *)(param_1 + 0x84);
        goto LAB_180031b2b;
      }
    }
  }
LAB_180031b18:
  uVar3 = 0;
  *param_2 = *(undefined8 *)_BADOFF_exref;
  param_2[1] = 0;
LAB_180031b2b:
  *(undefined4 *)(param_2 + 2) = uVar3;
  return param_2;
}

