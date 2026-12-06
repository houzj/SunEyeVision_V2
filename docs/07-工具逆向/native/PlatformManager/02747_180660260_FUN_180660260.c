
void FUN_180660260(undefined8 param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  undefined1 auStackX_10 [8];
  
  cVar1 = *(char *)((longlong)param_2 + 0x19);
  while (cVar1 == '\0') {
    FUN_180660260(param_1,param_2[2]);
    plVar2 = (longlong *)*param_2;
    FUN_180596730(param_2 + 5,auStackX_10,*(undefined8 *)param_2[5],(undefined8 *)param_2[5]);
    __3_YAXPEAX_Z(param_2[5]);
    __3_YAXPEAX_Z(param_2);
    param_2 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  return;
}

