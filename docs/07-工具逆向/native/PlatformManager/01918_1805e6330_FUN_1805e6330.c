
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e6330(void)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined1 *puStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined1 uStack_38;
  undefined7 uStack_37;
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_20 = 0xf;
  uStack_28 = 0;
  uStack_38 = 0;
  uStack_40 = 0xffffffff;
  uStack_3c = 0;
  FUN_180577de0(&uStack_38,&UNK_1807c90ad,0);
  puStack_58 = &uStack_38;
  iVar2 = FUN_180677490();
  if (iVar2 == 0) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    (**(code **)(lRam0000000180879460 + 0x28))(0x180879460,&uStack_40);
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_50 = &UNK_1807d9200;
      puStack_58 = (undefined1 *)CONCAT44(puStack_58._4_4_,0x17d3);
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807d91d0);
    }
  }
  if (0xf < uStack_20) {
    __3_YAXPEAX_Z(CONCAT71(uStack_37,uStack_38));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

