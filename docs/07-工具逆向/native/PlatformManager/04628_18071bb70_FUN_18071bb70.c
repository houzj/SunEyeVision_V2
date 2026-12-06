
undefined8 *
FUN_18071bb70(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = (undefined8 *)func_0x000180745d1e((longlong)**(int **)(param_1 + 8));
  func_0x000180746610(puVar1,0,(longlong)**(int **)(param_1 + 8),param_4,uVar2);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 8);
    *puVar1 = &UNK_18076f9d0;
    puVar1[1] = uVar2;
    *(undefined4 *)(puVar1 + 2) = 0;
    FUN_18071bce0(puVar1);
  }
  return puVar1;
}

