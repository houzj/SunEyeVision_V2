
undefined8 * FUN_180081ff0(longlong *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong *plVar3;
  
  plVar3 = (longlong *)0x0;
  if (((longlong *)*param_1 != (longlong *)0x0) &&
     (puVar1 = *(undefined8 **)*param_1, plVar3 = (longlong *)0x0, puVar1 != (undefined8 *)0x0)) {
    plVar3 = (longlong *)*puVar1;
  }
  lVar2 = param_1[2];
  *param_2 = 0;
  param_2[1] = 0;
  param_2[2] = lVar2 + -1;
  if ((plVar3 != (longlong *)0x0) && ((undefined8 *)*plVar3 != (undefined8 *)0x0)) {
    *param_2 = *(undefined8 *)*plVar3;
  }
  return param_2;
}

