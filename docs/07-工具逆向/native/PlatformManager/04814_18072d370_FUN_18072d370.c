
undefined1
FUN_18072d370(undefined8 param_1,undefined4 param_2,longlong param_3,longlong *param_4,
             undefined8 param_5)

{
  undefined1 uVar1;
  undefined8 *puVar2;
  undefined **ppuVar3;
  undefined *puStack_50;
  longlong *plStack_48;
  undefined *puStack_40;
  undefined8 uStack_38;
  undefined *puStack_30;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined8 uStack_18;
  
  puStack_40 = &UNK_180771818;
  uStack_38 = param_5;
  if (*(longlong *)(param_3 + 0x40) == 0) {
    puStack_50 = &UNK_1807717d8;
    plStack_48 = param_4;
    uVar1 = FUN_180731fd0();
    puStack_50 = &UNK_1807717d8;
    ppuVar3 = &puStack_50;
  }
  else {
    puVar2 = (undefined8 *)(**(code **)(*param_4 + 0xb0))(param_4,&puStack_50);
    uStack_18 = *puVar2;
    uStack_20 = *(undefined8 *)(param_3 + 0x48);
    uStack_28 = *(undefined8 *)(param_3 + 0x40);
    puStack_30 = &UNK_180771840;
    uVar1 = FUN_180731fd0(param_1,param_2,param_3,&puStack_30,&puStack_40);
    puStack_30 = &UNK_180771840;
    ppuVar3 = &puStack_30;
  }
  func_0x00018072ea90(ppuVar3);
  return uVar1;
}

