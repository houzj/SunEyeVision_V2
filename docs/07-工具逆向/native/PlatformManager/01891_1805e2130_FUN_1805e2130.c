
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e2130(longlong param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined4 in_stack_00000028;
  undefined1 auStack_c8 [32];
  undefined1 *puStack_a8;
  undefined *puStack_a0;
  undefined1 *puStack_98;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_68 = 0xf;
  uStack_70 = 0;
  uStack_80 = 0;
  FUN_180577de0(&uStack_80,&UNK_1807c90ad,0);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  puStack_98 = &uStack_80;
  puStack_a0 = (undefined *)CONCAT44(puStack_a0._4_4_,uVar1);
  puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,in_stack_00000028);
  FUN_180688ae0();
  puVar5 = &uStack_80;
  if (0xf < uStack_68) {
    puVar5 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
  }
  puStack_a0 = (undefined *)((ulonglong)puStack_a0 & 0xffffffffffffff00);
  puStack_a8 = &uStack_60;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_70,uVar1);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(0);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_a0 = (undefined *)((ulonglong)puStack_a0 & 0xffffffff00000000);
      puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1316);
      FUN_18057a4b0(uVar4,0,&UNK_1807d8130,&UNK_1807d8160);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_a0 = &UNK_1807d59d8;
      puStack_a8 = (undefined1 *)CONCAT44(puStack_a8._4_4_,0x1314);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807d8160);
    }
  }
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

