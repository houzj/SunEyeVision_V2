
int FUN_18062bbc0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                 longlong *param_5)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 uStackX_8;
  
  lVar1 = *param_2;
  lVar8 = -1;
  uStackX_8 = param_1;
  if ((param_2[1] - lVar1 & 0xffffffffffffffe0U) == 0x40) {
    puVar7 = (undefined8 *)(lVar1 + 0x20);
    if (0xf < *(ulonglong *)(lVar1 + 0x38)) {
      puVar7 = (undefined8 *)*puVar7;
    }
    uVar4 = atoi(puVar7);
    uStackX_8 = CONCAT44(uStackX_8._4_4_,0xffffffff);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar5 = FUN_1805e5fd0(0x180879580,uVar4,&uStackX_8);
    if (iVar5 == 0) {
      _snprintf(param_3,param_4 + -1,&UNK_1807e1990,&UNK_1807d7774,(undefined4)uStackX_8);
      goto code_r0x00018062bd30;
    }
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807e2098,&UNK_1807e20d0,0x17e8,uVar4);
    }
  }
  else {
    iVar5 = -0x1ffffef7;
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      lVar1 = param_2[1];
      lVar2 = *param_2;
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807deda0,&UNK_1807e20d0,0x17e1,2,lVar1 - lVar2 >> 5);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar5);
code_r0x00018062bd30:
  do {
    lVar8 = lVar8 + 1;
  } while (*(char *)(param_3 + lVar8) != '\0');
  *param_5 = lVar8;
  return iVar5;
}

