
void FUN_1800860b0(undefined8 *param_1)

{
  *param_1 = tinyxml2::XMLPrinter::vftable;
  if ((undefined8 *)param_1[0x22] != param_1 + 0x23) {
    operator_delete__((undefined8 *)param_1[0x22]);
  }
  if ((undefined8 *)param_1[2] != param_1 + 3) {
    operator_delete__((undefined8 *)param_1[2]);
  }
  *param_1 = tinyxml2::XMLVisitor::vftable;
  return;
}

