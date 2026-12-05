
void FUN_180574200(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  *param_1 = &UNK_1807c5b70;
  FUN_1805713a0(param_1 + 4,uRam000000018085ce30,param_3,param_4,0xfffffffffffffffe);
  FUN_1805713a0(param_1 + 5,uRam000000018085ce30);
  FUN_1805713a0(param_1 + 6,uRam000000018085ce30);
  if ((param_1 != puRam0000000180879180) &&
     (puVar1 = (undefined8 *)param_1[7], puVar1 != (undefined8 *)0x0)) {
    (**(code **)*puVar1)(puVar1,1);
  }
  FUN_1805714c0(param_1 + 1);
  *param_1 = &UNK_18076cc70;
  return;
}

