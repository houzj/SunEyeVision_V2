
undefined8 * FUN_1806a7890(longlong param_1,undefined8 *param_2,longlong param_3,int param_4)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uStackX_8;
  
  if (((**(longlong **)(param_1 + 0x38) == param_1 + 0x80) && (param_4 == 1)) &&
     (*(longlong *)(param_1 + 0x78) == 0)) {
    param_3 = param_3 + -2;
  }
  if (*(longlong *)(param_1 + 0x90) != 0) {
    cVar1 = FUN_1806a7f50();
    if (cVar1 != '\0') {
      if ((param_3 != 0) || (param_4 != 1)) {
        iVar2 = _fseeki64(*(undefined8 *)(param_1 + 0x90),param_3,param_4);
        if (iVar2 != 0) goto code_r0x0001806a7939;
      }
      iVar2 = fgetpos(*(undefined8 *)(param_1 + 0x90),&uStackX_8);
      if (iVar2 == 0) {
        func_0x0001806a8180(param_1);
        *param_2 = 0;
        param_2[1] = uStackX_8;
        uVar3 = *(undefined4 *)(param_1 + 0x84);
        goto code_r0x0001806a794c;
      }
    }
  }
code_r0x0001806a7939:
  uVar3 = 0;
  *param_2 = *(undefined8 *)__BADOFF_std__3_JB_exref;
  param_2[1] = 0;
code_r0x0001806a794c:
  *(undefined4 *)(param_2 + 2) = uVar3;
  return param_2;
}

