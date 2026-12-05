
longlong FUN_1805b36c0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = FUN_1805b3dd0();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if (lVar1 + 0x20 != 0) {
    FUN_180581460(lVar1 + 0x20,*param_3);
    *(undefined8 *)(lVar1 + 0x40) = 0;
    *(undefined8 *)(lVar1 + 0x48) = 0;
    uVar2 = FUN_180596c10();
    *(undefined8 *)(lVar1 + 0x40) = uVar2;
  }
  return lVar1;
}

