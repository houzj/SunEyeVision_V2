
longlong FUN_1800b53c0(undefined8 param_1,undefined4 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  
  lVar3 = FUN_18007f150();
  *(undefined2 *)(lVar3 + 0x18) = 0;
  if ((undefined4 *)(lVar3 + 0x20) != (undefined4 *)0x0) {
    puVar4 = (undefined8 *)(lVar3 + 0x28);
    *(undefined4 *)(lVar3 + 0x20) = *param_2;
    puVar1 = (undefined8 *)(param_2 + 2);
    *puVar4 = 0;
    *(undefined8 *)(lVar3 + 0x30) = 0;
    if (puVar4 != puVar1) {
      *(undefined8 *)(lVar3 + 0x30) = *(undefined8 *)(param_2 + 4);
      *(undefined8 *)(param_2 + 4) = 0;
      uVar2 = *puVar4;
      *puVar4 = *puVar1;
      *puVar1 = uVar2;
    }
  }
  return lVar3;
}

