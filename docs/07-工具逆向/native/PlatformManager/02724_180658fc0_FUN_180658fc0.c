
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180658fc0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,int param_4,
                  undefined1 *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  undefined1 *puStack_68;
  undefined8 uStack_60;
  undefined8 *puStack_58;
  int iStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar1 = FUN_1806982f0(0x1808f6a10,param_2);
  if (cVar1 == '\0') {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18057a310();
      uStack_60 = CONCAT44(uStack_60._4_4_,param_2);
      puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x7c);
      puStack_58 = param_3;
      FUN_18057a4b0(uVar3,4,&UNK_1807e6388,&UNK_1807e6358);
    }
    goto code_r0x000180659260;
  }
  if (param_4 < 1) {
    param_4 = 3000;
  }
  else {
    if (param_4 < 0x7531) {
      if (param_4 < 0xbb9) goto code_r0x0001806590aa;
    }
    else {
      param_4 = 30000;
    }
    param_4 = param_4 + -200;
  }
code_r0x0001806590aa:
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  puStack_68 = &uStack_40;
  iVar2 = FUN_1805e2520(0x180879580,param_2,&UNK_1807e64f0,param_4);
  if (iVar2 == 0) {
    FUN_180577de0(param_5,&UNK_1807c90ad,0);
    puStack_68 = param_5;
    iVar2 = FUN_1806586b0();
    if (iVar2 == 0) {
      cVar1 = FUN_18057a5b0(2);
      if (cVar1 != '\0') {
        uVar3 = *(undefined8 *)(param_5 + 0x10);
        uVar4 = FUN_18057a310();
        puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x93);
        uStack_60 = uVar3;
        FUN_18057a4b0(uVar4,2,&UNK_1807e6570,&UNK_1807e6358);
      }
      uVar3 = FUN_1805d32d0();
      FUN_1805e2740(uVar3,param_2,&UNK_1807e64f0);
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar3 = FUN_18057a310();
        uStack_60 = CONCAT44(uStack_60._4_4_,param_2);
        puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x90);
        puStack_58 = param_3;
        FUN_18057a4b0(uVar3,4,&UNK_1807e6540,&UNK_1807e6358);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18057a310();
      uStack_60 = CONCAT44(uStack_60._4_4_,param_2);
      puStack_68 = (undefined1 *)CONCAT44(puStack_68._4_4_,0x87);
      puStack_58 = param_3;
      iStack_50 = iVar2;
      FUN_18057a4b0(uVar3,4,&UNK_1807e6508,&UNK_1807e6358);
    }
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
code_r0x000180659260:
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

