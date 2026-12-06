
undefined8 * FUN_1800102f0(undefined8 *param_1,ulonglong param_2)

{
  if ((param_2 & 2) != 0) {
    _eh_vector_destructor_iterator_
              (param_1,0x10,*(int *)(param_1 + -1),CAbstractUserModule::~CAbstractUserModule);
    if ((param_2 & 1) != 0) {
      operator_delete__(param_1 + -1);
    }
    return param_1 + -1;
  }
  *param_1 = CAbstractUserModule::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

