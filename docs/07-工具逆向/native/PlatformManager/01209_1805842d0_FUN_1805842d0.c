
undefined8 * FUN_1805842d0(longlong *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  bool bVar3;
  
  bVar3 = (undefined8 *)*param_1 == (undefined8 *)0x0;
  if (bVar3) {
    plVar1 = (longlong *)__Init_locale_std__CAPEAV_Locimp_12__N_Z(1);
  }
  else {
    plVar1 = *(longlong **)*param_1;
    (**(code **)(*plVar1 + 8))(plVar1);
  }
  *param_2 = plVar1;
  (**(code **)(*plVar1 + 8))();
  if ((bVar3) && (plVar1 != (longlong *)0x0)) {
    puVar2 = (undefined8 *)(**(code **)(*plVar1 + 0x10))(plVar1);
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  }
  if ((!bVar3) && (plVar1 != (longlong *)0x0)) {
    puVar2 = (undefined8 *)(**(code **)(*plVar1 + 0x10))(plVar1);
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  }
  return param_2;
}

