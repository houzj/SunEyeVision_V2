
undefined8 * FUN_1805733d0(undefined8 *param_1,uint param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  *param_1 = &UNK_1807c6060;
  if ((param_1 != puRam0000000180879168) &&
     (puVar1 = (undefined8 *)param_1[4], puVar1 != (undefined8 *)0x0)) {
    (**(code **)*puVar1)(puVar1,1,param_3,param_4,0xfffffffffffffffe);
  }
  FUN_1805714c0(param_1 + 1);
  *param_1 = &UNK_18076cc70;
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

