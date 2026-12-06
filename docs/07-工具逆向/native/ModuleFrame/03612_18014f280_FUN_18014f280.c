
undefined8 * FUN_18014f280(undefined8 *param_1,uint param_2)

{
  *param_1 = std::numpunct<wchar_t>::vftable;
  operator_delete__((void *)param_1[2]);
  operator_delete__((void *)param_1[4]);
  operator_delete__((void *)param_1[5]);
  *param_1 = _vftable__exref;
  *param_1 = _vftable__exref;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

