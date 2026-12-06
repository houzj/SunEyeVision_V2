
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a41b0(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_2a8 [32];
  undefined8 *puStack_288;
  longlong lStack_280;
  longlong lStack_278;
  longlong lStack_270;
  undefined *puStack_268;
  undefined8 *puStack_258;
  undefined4 uStack_250;
  undefined8 uStack_248;
  undefined1 uStack_240;
  undefined7 uStack_23f;
  longlong lStack_230;
  ulonglong uStack_228;
  char acStack_218 [512];
  ulonglong uStack_18;
  longlong lVar6;
  
  uStack_248 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_2a8;
  uStack_250 = 0;
  acStack_218[0] = '\0';
  puStack_258 = param_2;
  func_0x000180746610(acStack_218 + 1,0,0x1ff);
  lStack_270 = param_1 + 0xd8;
  if (0xf < *(ulonglong *)(param_1 + 0xf0)) {
    lStack_270 = *(longlong *)lStack_270;
  }
  lStack_278 = param_1 + 0xb8;
  if (0xf < *(ulonglong *)(param_1 + 0xd0)) {
    lStack_278 = *(longlong *)lStack_278;
  }
  lStack_280 = param_1 + 0x78;
  if (0xf < *(ulonglong *)(param_1 + 0x90)) {
    lStack_280 = *(longlong *)lStack_280;
  }
  puStack_288 = (undefined8 *)(param_1 + 0x58);
  if (0xf < *(ulonglong *)(param_1 + 0x70)) {
    puStack_288 = (undefined8 *)*puStack_288;
  }
  puStack_268 = &UNK_1807e5964;
  iVar3 = _snprintf(acStack_218,0x1ff,&UNK_1807eb8e8,0x7d7);
  uStack_228 = 0xf;
  lStack_230 = 0;
  uStack_240 = 0;
  FUN_180577de0(&uStack_240,&UNK_1807c90ad);
  if (iVar3 < 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_288 = (undefined8 *)CONCAT44(puStack_288._4_4_,0x167);
      FUN_18057a4b0(uVar4,4,&UNK_1807e5a10,&UNK_1807eb860);
    }
  }
  else {
    if (acStack_218[0] == '\0') {
      lVar5 = 0;
    }
    else {
      lVar6 = -1;
      do {
        lVar5 = lVar6 + 1;
        lVar1 = lVar6 + 1;
        lVar6 = lVar5;
      } while (acStack_218[lVar1] != '\0');
    }
    FUN_180577de0(&uStack_240,acStack_218,lVar5);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  if (uStack_228 < 0x10) {
    if (lStack_230 != -1) {
      memmove(param_2,&uStack_240);
    }
  }
  else {
    *param_2 = CONCAT71(uStack_23f,uStack_240);
  }
  param_2[2] = lStack_230;
  param_2[3] = uStack_228;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_2a8);
  return;
}

