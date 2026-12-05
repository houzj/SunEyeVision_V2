
undefined8 * FUN_180086130(undefined8 *param_1,uint param_2)

{
  *param_1 = tinyxml2::XMLPrinter::vftable;
  if ((undefined8 *)param_1[0x22] != param_1 + 0x23) {
    operator_delete__((undefined8 *)param_1[0x22]);
  }
  if ((undefined8 *)param_1[2] != param_1 + 3) {
    operator_delete__((undefined8 *)param_1[2]);
  }
  *param_1 = tinyxml2::XMLVisitor::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

