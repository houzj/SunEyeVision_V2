
void FUN_1805c2650(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  *param_1 = &UNK_1807d4448;
  if (param_1[0xb] != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  uVar3 = 0xfffffffffffffffe;
  *param_1 = &UNK_1807ec820;
  puVar2 = (undefined8 *)param_1[5];
  while (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)puVar2[9];
    (**(code **)*puVar2)(puVar2,1,param_3,param_4,uVar3);
    puVar2 = puVar1;
  }
  if (param_1[7] != 0x180879250) {
    ___V_YAXPEAX_Z();
  }
  *param_1 = &UNK_1807ec800;
  return;
}

