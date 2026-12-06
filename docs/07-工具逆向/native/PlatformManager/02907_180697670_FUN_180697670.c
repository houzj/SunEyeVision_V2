
undefined8 * FUN_180697670(undefined8 *param_1,uint param_2)

{
  undefined1 auStackX_8 [8];
  
  *param_1 = &UNK_1807e9900;
  FUN_18059fb00(param_1 + 6,auStackX_8,*(undefined8 *)param_1[6],(undefined8 *)param_1[6]);
  __3_YAXPEAX_Z(param_1[6]);
  DeleteCriticalSection(param_1 + 1);
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

