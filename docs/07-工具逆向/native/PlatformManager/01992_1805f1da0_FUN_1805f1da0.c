
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f1da0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined1 param_7,undefined4 param_8,
                  undefined4 param_9,undefined8 param_10,undefined8 param_11)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_108 [32];
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  undefined8 uStack_d8;
  undefined1 uStack_d0;
  undefined4 uStack_c8;
  undefined4 uStack_c0;
  undefined1 *puStack_b8;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  uStack_a8 = param_11;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
  puStack_b8 = &uStack_78;
  uStack_c0 = param_9;
  uStack_c8 = param_8;
  uStack_d0 = param_7;
  uStack_d8 = param_6;
  puStack_e0 = (undefined *)param_5;
  puStack_e8 = (undefined1 *)param_4;
  FUN_180666bb0();
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
  puVar5 = &uStack_78;
  if (0xf < uStack_60) {
    puVar5 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
  }
  puStack_e0 = (undefined *)CONCAT71(puStack_e0._1_7_,1);
  puStack_e8 = &uStack_98;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_68,uVar1);
  if (iVar3 == 0) {
    iVar3 = FUN_180667650();
    if ((iVar3 == 0) || (cVar2 = FUN_18057a5b0(4), cVar2 == '\0')) goto code_r0x0001805f1f3f;
    uVar4 = FUN_18057a310();
    puStack_e0 = &UNK_1807db588;
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x226b);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805f1f3f;
    uVar4 = FUN_18057a310();
    puStack_e0 = &UNK_1807d59d8;
    puStack_e8 = (undefined1 *)CONCAT44(puStack_e8._4_4_,0x2269);
  }
  FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807db5a8);
code_r0x0001805f1f3f:
  if (0xf < uStack_80) {
    __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
  }
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_108);
  return;
}

