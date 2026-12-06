
undefined4 FUN_1805abf90(longlong param_1,longlong param_2,int param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  ulonglong uVar9;
  undefined4 uVar10;
  undefined8 in_stack_ffffffffffffffa0;
  undefined8 in_stack_ffffffffffffffa8;
  undefined8 *puStack_30;
  undefined8 *puStack_28;
  undefined8 uStack_20;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807cecf0,&UNK_1807cecc0,0x185);
  }
  if ((param_2 == 0) || (param_3 < 1)) {
    return 0xe0000001;
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar3 = FUN_1805f5520(0x180879580);
  if (cVar3 == '\0') {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807cca48,&UNK_1807cecc0,0x191);
    }
    uVar10 = 0xe0000718;
  }
  else {
    puStack_30 = (undefined8 *)0x0;
    puStack_28 = (undefined8 *)0x0;
    uStack_20 = 0;
    iVar4 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_30);
    puVar2 = puStack_28;
    puVar1 = puStack_30;
    if ((iVar4 == 0) && (uVar9 = (longlong)puStack_28 - (longlong)puStack_30 >> 5, 4 < uVar9)) {
      puVar7 = puStack_30;
      if (0xf < (ulonglong)puStack_30[3]) {
        puVar7 = (undefined8 *)*puStack_30;
      }
      uVar5 = atoi(puVar7);
      *(undefined4 *)(param_1 + 0x154) = uVar5;
      puVar7 = puVar1 + 4;
      if (0xf < (ulonglong)puVar1[7]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      uVar5 = atoi(puVar7);
      *(undefined4 *)(param_1 + 0x78) = uVar5;
      puVar7 = (undefined8 *)(param_1 + 0x10);
      if (puVar7 != puVar1 + 8) {
        FUN_180577f30(puVar7,puVar1 + 8,0,0xffffffffffffffff);
      }
      if ((undefined8 *)(param_1 + 0x30) != puVar1 + 0xc) {
        FUN_180577f30((undefined8 *)(param_1 + 0x30),puVar1 + 0xc,0,0xffffffffffffffff);
      }
      puVar8 = puVar1 + 0x10;
      if (0xf < (ulonglong)puVar1[0x13]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      uVar5 = atoi(puVar8);
      *(undefined4 *)(param_1 + 0xe8) = uVar5;
      puVar8 = (undefined8 *)(param_1 + 0xf0);
      if (uVar9 < 6) {
        FUN_180577de0(puVar8,&UNK_1807c90ad,0);
      }
      else if (puVar8 != puVar1 + 0x14) {
        FUN_180577f30(puVar8,puVar1 + 0x14,0,0xffffffffffffffff);
      }
      *(undefined1 *)(param_1 + 0x7d) = 1;
      *(undefined1 *)(param_1 + 0xed) = 0;
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        if (0xf < *(ulonglong *)(param_1 + 0x108)) {
          puVar8 = (undefined8 *)*puVar8;
        }
        if (0xf < *(ulonglong *)(param_1 + 0x28)) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        FUN_18057a4b0(0x180879360,2,&UNK_1807cec40,&UNK_1807cecc0,0x1ba,
                      CONCAT44(uVar10,*(undefined4 *)(param_1 + 0x154)),puVar7,
                      *(undefined4 *)(param_1 + 0xe8),puVar8);
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      if (lRam0000000180879478 != 0) {
        SetEvent();
      }
      uVar10 = 0;
      for (puVar7 = puVar1; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
    }
    else {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807cca18,&UNK_1807cecc0,0x19c,
                      (longlong)puVar2 - (longlong)puVar1 >> 5,CONCAT44(uVar5,5));
      }
      uVar10 = 0xe0000109;
      puVar7 = puVar1;
      if (puVar1 == (undefined8 *)0x0) goto code_r0x0001805ac361;
      for (; puVar7 != puVar2; puVar7 = puVar7 + 4) {
        if (0xf < (ulonglong)puVar7[3]) {
          __3_YAXPEAX_Z(*puVar7);
        }
        puVar7[3] = 0xf;
        puVar7[2] = 0;
        *(undefined1 *)puVar7 = 0;
      }
    }
    __3_YAXPEAX_Z(puVar1);
  }
code_r0x0001805ac361:
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807cec90,&UNK_1807cecc0,0x1c0);
  }
  return uVar10;
}

