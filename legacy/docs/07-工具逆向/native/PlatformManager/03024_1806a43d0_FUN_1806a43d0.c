
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a43d0(longlong param_1)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined1 *puVar8;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  int iStack_50;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  ulonglong uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_1807c90ad,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar2 = (**(code **)(*(longlong *)(param_1 + -0x218) + 0x58))();
  iVar3 = FUN_1805e5de0(0x180879580,uVar2,2,&uStack_40);
  uVar7 = uStack_28;
  if (iVar3 == 0) {
    puVar8 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    puVar5 = &uStack_40;
    if (0xf < uStack_28) {
      puVar5 = puVar8;
    }
    uVar6 = 4;
    if (uStack_30 < 4) {
      uVar6 = uStack_30;
    }
    if (uVar6 != 0) {
      func_0x00018074660a(puVar5,&UNK_1807c90a8,uVar6);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_58 = 0x180;
      iStack_50 = iVar3;
      FUN_18057a4b0(uVar4,4,&UNK_1807eb808,&UNK_1807eb888);
    }
    puVar8 = (undefined1 *)CONCAT71(uStack_3f,uStack_40);
    uVar7 = uStack_28;
  }
  if (0xf < uVar7) {
    __3_YAXPEAX_Z(puVar8);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

