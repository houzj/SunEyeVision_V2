
longlong FUN_1806a9cc0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_1805a5010();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x20) = *(undefined4 *)*param_3;
    *(undefined8 *)(lVar1 + 0x50) = 0xf;
    *(undefined8 *)(lVar1 + 0x48) = 0;
    *(undefined1 *)(lVar1 + 0x38) = 0;
    *(undefined8 *)(lVar1 + 0x28) = 0;
    *(undefined8 *)(lVar1 + 0x30) = 0;
    FUN_180577de0((undefined1 *)(lVar1 + 0x38),&UNK_1807c90ad,0);
  }
  return lVar1;
}

