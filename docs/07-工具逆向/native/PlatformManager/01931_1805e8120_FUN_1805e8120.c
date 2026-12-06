
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e8120(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_88 [32];
  undefined8 uStack_68;
  undefined *puStack_60;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  FUN_18067b8d0();
  FUN_180577de0(param_4,&UNK_1807c90ad,0);
  puVar5 = &uStack_40;
  if (0xf < uStack_28) {
    puVar5 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
  }
  puStack_60 = (undefined *)CONCAT71(puStack_60._1_7_,1);
  uStack_68 = param_4;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_30,uVar1);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_68 = CONCAT44(uStack_68._4_4_,0x1938);
      FUN_18057a4b0(uVar4,0,&UNK_1807d9878,&UNK_1807d9898);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_60 = &UNK_1807d59d8;
      uStack_68 = CONCAT44(uStack_68._4_4_,0x1936);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d9898);
    }
  }
  if (0xf < uStack_28) {
    __3_YAXPEAX_Z(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

