
undefined8 * FUN_18001c900(longlong *param_1,undefined8 *param_2)

{
  _Locimp *p_Var1;
  undefined8 *puVar2;
  bool bVar3;
  
  bVar3 = (undefined8 *)*param_1 == (undefined8 *)0x0;
  if (bVar3) {
    p_Var1 = std::locale::_Init(true);
  }
  else {
    p_Var1 = *(_Locimp **)*param_1;
    (**(code **)(*(longlong *)p_Var1 + 8))(p_Var1);
  }
  *param_2 = p_Var1;
  (**(code **)(*(longlong *)p_Var1 + 8))();
  if ((bVar3) && (p_Var1 != (_Locimp *)0x0)) {
    puVar2 = (undefined8 *)(**(code **)(*(longlong *)p_Var1 + 0x10))(p_Var1);
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  }
  if ((!bVar3) && (p_Var1 != (_Locimp *)0x0)) {
    puVar2 = (undefined8 *)(**(code **)(*(longlong *)p_Var1 + 0x10))(p_Var1);
    if (puVar2 != (undefined8 *)0x0) {
      (**(code **)*puVar2)(puVar2,1);
    }
  }
  return param_2;
}

