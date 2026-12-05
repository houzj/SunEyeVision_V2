
undefined8 * FUN_180031b50(longlong param_1,undefined8 *param_2,longlong *param_3)

{
  longlong _Offset;
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  longlong local_res8;
  
  local_res8 = param_3[1];
  _Offset = *param_3;
  if (*(longlong *)(param_1 + 0x90) != 0) {
    cVar1 = FUN_180034e30();
    if (cVar1 != '\0') {
      iVar2 = fsetpos(*(FILE **)(param_1 + 0x90),&local_res8);
      if (iVar2 == 0) {
        if (_Offset != 0) {
          iVar2 = _fseeki64(*(FILE **)(param_1 + 0x90),_Offset,1);
          if (iVar2 != 0) goto LAB_180031bfe;
        }
        iVar2 = fgetpos(*(FILE **)(param_1 + 0x90),&local_res8);
        if (iVar2 == 0) {
          *(int *)(param_1 + 0x84) = (int)param_3[2];
          FUN_180035060(param_1);
          *param_2 = 0;
          param_2[1] = local_res8;
          uVar3 = *(undefined4 *)(param_1 + 0x84);
          goto LAB_180031c11;
        }
      }
    }
  }
LAB_180031bfe:
  uVar3 = 0;
  *param_2 = *(undefined8 *)_BADOFF_exref;
  param_2[1] = 0;
LAB_180031c11:
  *(undefined4 *)(param_2 + 2) = uVar3;
  return param_2;
}

