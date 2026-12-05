
int FUN_18062faf0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar8;
  undefined8 in_stack_ffffffffffffffe0;
  
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  lVar7 = *param_2;
  if ((param_2[1] - lVar7 & 0xffffffffffffffe0U) == 0x40) {
    puVar6 = (undefined8 *)(lVar7 + 0x20);
    if (0xf < *(ulonglong *)(lVar7 + 0x38)) {
      puVar6 = (undefined8 *)*puVar6;
    }
    uVar3 = atoi(puVar6);
    uVar8 = extraout_XMM0_Da;
    if ((uRam0000000180976944 & 1) == 0) {
      uRam0000000180976944 = uRam0000000180976944 | 1;
      puRam0000000180976948 = &UNK_1807ecd40;
      uRam0000000180976950 = 0;
      uRam0000000180976958 = 0;
      uVar8 = FUN_180745c88(FUN_18075fac0);
    }
    iVar4 = FUN_1806b4890(uVar8,uVar3);
    if (iVar4 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7774);
      goto code_r0x00018062fc4d;
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807e2960,0x1ae5,&UNK_1807e2a60);
    }
  }
  else {
    iVar4 = -0x1ffffef7;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar7 = param_2[1];
      lVar1 = *param_2;
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807deda0,&UNK_1807e2960,0x1ae2,CONCAT44(uVar8,2),
                    lVar7 - lVar1 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar4);
code_r0x00018062fc4d:
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)(param_3 + lVar7) != '\0');
  *param_5 = lVar7;
  return iVar4;
}

