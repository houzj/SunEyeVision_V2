
undefined8 * FUN_1800b9b10(undefined8 *param_1,uint param_2)

{
  BOOL BVar1;
  
  *param_1 = CVirtualTargetNode::vftable;
  BVar1 = CloseHandle((HANDLE)param_1[0x25]);
  if (BVar1 == 0) {
    GetLastError();
  }
  FUN_18001de70(param_1);
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

