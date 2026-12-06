
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805df790(longlong param_1,uint param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined1 *puVar4;
  undefined1 auStack_98 [32];
  undefined1 *puStack_78;
  uint uStack_70;
  undefined4 uStack_68;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x10fd);
    FUN_18057a4b0(uVar3,2,&UNK_1807d7960,&UNK_1807d7980);
  }
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar2 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_18 = 0xf;
  uStack_20 = 0;
  uStack_30 = 0;
  FUN_18066a130();
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
  puVar4 = &uStack_30;
  if (0xf < uStack_18) {
    puVar4 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
  }
  uStack_70 = uStack_70 & 0xffffff00;
  puStack_78 = &uStack_50;
  uVar2 = FUN_1805de710(param_1,puVar4,uStack_20,uVar2);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18057a310();
    puStack_78 = (undefined1 *)CONCAT44(puStack_78._4_4_,0x1104);
    uStack_70 = param_2;
    uStack_68 = uVar2;
    FUN_18057a4b0(uVar3,2,&UNK_1807d7930,&UNK_1807d7980);
  }
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  if (0xf < uStack_18) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

