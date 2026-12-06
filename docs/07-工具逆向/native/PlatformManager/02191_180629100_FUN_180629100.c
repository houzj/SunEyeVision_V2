
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180629100(undefined8 param_1,longlong *param_2,longlong param_3,ulonglong param_4,
                  ulonglong *param_5)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  undefined1 auStack_98 [32];
  undefined1 *puStack_78;
  ulonglong uStack_70;
  ulonglong uStack_68;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  longlong lStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  lVar1 = *param_2;
  if ((param_2[1] - lVar1 & 0xffffffffffffffe0U) == 0x40) {
    puVar8 = (undefined8 *)(lVar1 + 0x20);
    if (0xf < *(ulonglong *)(lVar1 + 0x38)) {
      puVar8 = (undefined8 *)*puVar8;
    }
    uVar4 = atoi(puVar8);
    uStack_38 = 0xf;
    lStack_40 = 0;
    uStack_50 = 0;
    FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar5 = FUN_1805eb3d0(0x180879580,uVar4,&uStack_50);
    if (iVar5 != 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_70 = CONCAT44(uStack_70._4_4_,iVar5);
        puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x1622);
        FUN_18057a4b0(uVar6,4,&UNK_1807e1618,&UNK_1807e16f8);
      }
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
      }
      goto code_r0x000180629274;
    }
    *param_5 = lStack_40 + 4U;
    if (param_4 < lStack_40 + 4U) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_68 = *param_5;
        puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x1628);
        uStack_70 = param_4;
        FUN_18057a4b0(uVar6,4,&UNK_1807e1690,&UNK_1807e16f8);
      }
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
      }
      goto code_r0x000180629398;
    }
    puStack_78 = &uStack_50;
    if (0xf < uStack_38) {
      puStack_78 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
    }
    _snprintf(param_3,param_4 - 1,&UNK_1807e1688,&UNK_1807d7774);
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
    }
  }
  else {
    iVar5 = -0x1ffffef7;
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      lVar1 = param_2[1];
      lVar2 = *param_2;
      uVar6 = FUN_18057a310();
      puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x1618);
      uStack_70 = lVar1 - lVar2 >> 5;
      FUN_18057a4b0(uVar6,4,&UNK_1807e16c0,&UNK_1807e16f8);
    }
code_r0x000180629274:
    _snprintf(param_3,param_4 - 1,&UNK_1807d7c04,iVar5);
  }
  uVar7 = 0xffffffffffffffff;
  do {
    uVar7 = uVar7 + 1;
  } while (*(char *)(param_3 + uVar7) != '\0');
  *param_5 = uVar7;
  cVar3 = FUN_18057a5b0(1);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    uStack_70 = CONCAT44(uStack_70._4_4_,iVar5);
    puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x1635);
    FUN_18057a4b0(uVar6,1,&UNK_1807e1788,&UNK_1807e16f8);
  }
code_r0x000180629398:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

