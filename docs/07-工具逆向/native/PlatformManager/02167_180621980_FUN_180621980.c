
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180621980(undefined8 param_1,longlong *param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  char *pcVar5;
  longlong lVar6;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined1 *puStack_c0;
  longlong lStack_b8;
  undefined4 auStack_a8 [2];
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_c8 = 0x112d;
    FUN_18057a4b0(uVar4,2,&UNK_1807e0498,&UNK_1807e04c0);
  }
  uStack_40 = 0xf;
  lVar6 = 0;
  uStack_48 = 0;
  uStack_58 = 0;
  FUN_180577de0(&uStack_58,&UNK_1807c90ad);
  lVar1 = *param_2;
  if ((param_2[1] - lVar1 & 0xffffffffffffffe0U) == 0x40) {
    pcVar5 = (char *)(lVar1 + 0x20);
    if (0xf < *(ulonglong *)(lVar1 + 0x38)) {
      pcVar5 = *(char **)pcVar5;
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    if (*pcVar5 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (pcVar5[lVar6] != '\0');
    }
    FUN_180577de0(&uStack_78,pcVar5,lVar6);
    auStack_a8[0] = 0;
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar3 = FUN_1805db2b0(0x180879580,&uStack_78,auStack_a8,&uStack_98);
    if (iVar3 == 0) {
      puStack_c0 = &uStack_98;
      if (0xf < uStack_80) {
        puStack_c0 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      }
      uStack_c8 = 1;
      _snprintf(param_3,param_4 + -1,&UNK_1807e05a8,auStack_a8[0]);
    }
    else {
      _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar3);
    }
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
    uStack_98 = 0;
    uStack_88 = 0;
    uStack_80 = 0xf;
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      lVar1 = param_2[1];
      lVar6 = *param_2;
      uVar4 = FUN_18057a310();
      puStack_c0 = (undefined1 *)CONCAT44(puStack_c0._4_4_,2);
      uStack_c8 = 0x1132;
      lStack_b8 = lVar1 - lVar6 >> 5;
      FUN_18057a4b0(uVar4,4,&UNK_1807deda0,&UNK_1807e04c0);
    }
  }
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_c8 = 0x113f;
    FUN_18057a4b0(uVar4,2,&UNK_1807e0580,&UNK_1807e04c0);
  }
  if (0xf < uStack_40) {
    __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_e8);
  return;
}

