
void FUN_1806ac930(longlong param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  
  FUN_1806ac500();
  do {
    puVar1 = *(undefined8 **)(param_1 + 0x88);
    if ((puVar1 == (undefined8 *)(param_1 + 0x50)) ||
       (puVar3 = puVar1, puVar2 = (undefined8 *)0x0, puVar1 == (undefined8 *)0x0)) {
      return;
    }
    for (; puVar3 != (undefined8 *)(param_1 + 0x50); puVar3 = (undefined8 *)puVar3[7]) {
      puVar2 = puVar1;
      if (puVar3 == puVar1) {
        *(undefined8 *)(puVar3[6] + 0x38) = puVar3[7];
        *(undefined8 *)(puVar3[7] + 0x30) = puVar3[6];
        puVar3[7] = 0;
        puVar3[6] = 0;
        break;
      }
    }
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  } while( true );
}

