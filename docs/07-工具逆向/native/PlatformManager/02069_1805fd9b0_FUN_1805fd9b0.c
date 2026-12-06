
undefined8 FUN_1805fd9b0(longlong param_1,undefined *param_2,undefined4 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined *puStack_20;
  undefined4 uStack_18;
  
  uVar3 = 0xfffffffffffffffe;
  if (*(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) < 0x10) {
    FUN_1805fdf10(param_1 + 0x20);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x38);
  *(undefined8 **)(param_1 + 0x38) = puVar1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    uVar2 = *(undefined8 *)(param_1 + 0x10);
    *puVar1 = 0;
    puVar1[1] = 0;
    puStack_20 = &UNK_1807d45be;
    if (param_2 != (undefined *)0x0) {
      puStack_20 = param_2;
    }
    uStack_18 = param_3;
    FUN_1805fdb70(puVar1,&puStack_20,uVar2,param_4,uVar3,puVar1,puVar1);
  }
  return 1;
}

