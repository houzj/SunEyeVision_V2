
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fa780(longlong param_1,longlong param_2,undefined *param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_278 [32];
  undefined8 *puStack_258;
  undefined *puStack_250;
  undefined8 uStack_248;
  undefined8 auStack_238 [2];
  undefined1 uStack_228;
  undefined1 auStack_227 [511];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_278;
  if (param_3 == (undefined *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_250 = &UNK_1807dc6e8;
      puStack_258 = (undefined8 *)CONCAT44(puStack_258._4_4_,0x2822);
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807dc828);
    }
  }
  else {
    uStack_228 = 0;
    func_0x000180746610(auStack_227,0);
    auStack_238[0] = 0x1ff;
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(param_2 + lVar4) != '\0');
    puStack_258 = auStack_238;
    puStack_250 = param_3;
    iVar2 = FUN_18063c0c0(param_1 + 0x7d510,param_2,lVar4,&uStack_228);
    if (iVar2 == -0x1fffffee) {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_248 = auStack_238[0];
        puStack_250 = (undefined *)0x1ff;
        puStack_258 = (undefined8 *)CONCAT44(puStack_258._4_4_,0x2832);
        FUN_18057a4b0(uVar3,3,&UNK_1807dbe88,&UNK_1807dc828);
      }
    }
    else if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      uVar3 = FUN_18057a310();
      puStack_250 = (undefined *)CONCAT44(puStack_250._4_4_,iVar2);
      puStack_258 = (undefined8 *)CONCAT44(puStack_258._4_4_,0x2836);
      FUN_18057a4b0(uVar3,4,&UNK_1807dbd88,&UNK_1807dc828);
    }
    cVar1 = FUN_18057a5b0(1);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_258 = (undefined8 *)CONCAT44(puStack_258._4_4_,0x2838);
      FUN_18057a4b0(uVar3,1,&UNK_1807dc800,&UNK_1807dc828);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_278);
  return;
}

