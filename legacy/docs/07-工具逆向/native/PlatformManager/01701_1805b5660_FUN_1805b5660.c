
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b5660(longlong param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined *puVar5;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  undefined8 uStack_78;
  int iStack_68;
  undefined4 uStack_64;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  longlong lStack_50;
  ulonglong uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_18;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    uStack_88 = 0x140;
    FUN_18057a4b0(uVar3,2,&UNK_1807cf8b8,&UNK_1807cf880);
  }
  uStack_48 = 0xf;
  lStack_50 = 0;
  uStack_60 = 0;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  iStack_68 = 0;
  uStack_64 = 1;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  iVar2 = FUN_1805c9ec0();
  if (iVar2 == 0) {
    if (iStack_68 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_88 = 0x14e;
        FUN_18057a4b0(uVar3,2,&UNK_1807cf858,&UNK_1807cf880);
      }
      goto code_r0x0001805b58ad;
    }
    if (lStack_50 == 0) {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_88 = 0x157;
        FUN_18057a4b0(uVar3,3,&UNK_1807cf938,&UNK_1807cf880);
      }
    }
    else {
      if ((undefined1 *)(param_1 + 0x10) != &uStack_60) {
        FUN_180577f30((undefined1 *)(param_1 + 0x10),&uStack_60,0,0xffffffffffffffff);
      }
      if ((undefined1 *)(param_1 + 0x30) != &uStack_40) {
        FUN_180577f30((undefined1 *)(param_1 + 0x30),&uStack_40,0,0xffffffffffffffff);
      }
      *(undefined4 *)(param_1 + 0x78) = 0;
      *(undefined8 *)(param_1 + 0x174) = 0;
      *(undefined1 *)(param_1 + 0x7d) = 1;
      *(undefined1 *)(param_1 + 0x170) = 1;
      *(undefined1 *)(param_1 + 0xec) = 1;
      *(undefined1 *)(param_1 + 0x289) = 1;
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      if (lRam0000000180879478 != 0) {
        SetEvent();
      }
    }
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 == '\0') goto code_r0x0001805b58ad;
    uVar3 = FUN_18057a310();
    uStack_88 = 0x182;
    puVar5 = &UNK_1807cf958;
    uVar4 = 2;
  }
  else {
    cVar1 = FUN_18057a5b0(3);
    if (cVar1 == '\0') goto code_r0x0001805b58ad;
    uVar3 = FUN_18057a310();
    uStack_88 = 0x147;
    puVar5 = &UNK_1807cf830;
    uVar4 = 3;
  }
  FUN_18057a4b0(uVar3,uVar4,puVar5,&UNK_1807cf880);
code_r0x0001805b58ad:
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}

