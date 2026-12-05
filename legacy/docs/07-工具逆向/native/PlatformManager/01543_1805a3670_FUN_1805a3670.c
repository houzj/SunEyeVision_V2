
longlong FUN_1805a3670(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_1805a3b20();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    uVar1 = *(undefined4 *)*param_3;
    *(undefined4 *)(lVar2 + 0x20) = uVar1;
    *(undefined8 *)(lVar2 + 0x28) = 0;
    *(undefined8 *)(lVar2 + 0x30) = 0;
    uVar3 = FUN_1805a1900(uVar1,0,0);
    *(undefined8 *)(lVar2 + 0x28) = uVar3;
  }
  return lVar2;
}

