
void FUN_1807256c0(undefined8 param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined1 auStack_40 [8];
  undefined8 uStack_38;
  undefined2 uStack_30;
  undefined8 uStack_28;
  undefined8 *puStack_20;
  undefined8 *puStack_18;
  undefined8 uStack_10;
  
  uStack_38 = 0;
  uStack_30 = 0;
  uStack_28 = 0;
  puStack_20 = (undefined8 *)0x0;
  puStack_18 = (undefined8 *)0x0;
  uStack_10 = 0;
  puStack_18 = (undefined8 *)FUN_1807273e0(&puStack_18);
  puVar2 = (undefined8 *)func_0x000180745d1e(8);
  if (puVar2 == (undefined8 *)0x0) {
    puVar2 = (undefined8 *)0x0;
  }
  else {
    *puVar2 = &UNK_1807703f0;
  }
  puVar1 = puStack_20;
  if ((puVar2 != puStack_20) && (puVar1 = puVar2, puStack_20 != (undefined8 *)0x0)) {
    (**(code **)*puStack_20)(puStack_20,1);
  }
  puStack_20 = puVar1;
  FUN_180725550(&uStack_38,param_1,param_2,param_3,param_4);
  FUN_18071c5c0(&puStack_18);
  FUN_180727b40(&puStack_18,auStack_40,*puStack_18,puStack_18);
  func_0x000180745cac(puStack_18);
  if (puStack_20 != (undefined8 *)0x0) {
    (**(code **)*puStack_20)(puStack_20,1);
  }
  return;
}

