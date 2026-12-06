
undefined8 * FUN_1806a7970(longlong param_1,undefined8 *param_2,longlong *param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lStackX_8;
  
  lStackX_8 = param_3[1];
  lVar1 = *param_3;
  if (*(longlong *)(param_1 + 0x90) != 0) {
    cVar2 = FUN_1806a7f50();
    if (cVar2 != '\0') {
      iVar3 = fsetpos(*(undefined8 *)(param_1 + 0x90),&lStackX_8);
      if (iVar3 == 0) {
        if (lVar1 != 0) {
          iVar3 = _fseeki64(*(undefined8 *)(param_1 + 0x90),lVar1,1);
          if (iVar3 != 0) goto code_r0x0001806a7a1e;
        }
        iVar3 = fgetpos(*(undefined8 *)(param_1 + 0x90),&lStackX_8);
        if (iVar3 == 0) {
          *(int *)(param_1 + 0x84) = (int)param_3[2];
          func_0x0001806a8180(param_1);
          *param_2 = 0;
          param_2[1] = lStackX_8;
          uVar4 = *(undefined4 *)(param_1 + 0x84);
          goto code_r0x0001806a7a31;
        }
      }
    }
  }
code_r0x0001806a7a1e:
  uVar4 = 0;
  *param_2 = *(undefined8 *)__BADOFF_std__3_JB_exref;
  param_2[1] = 0;
code_r0x0001806a7a31:
  *(undefined4 *)(param_2 + 2) = uVar4;
  return param_2;
}

