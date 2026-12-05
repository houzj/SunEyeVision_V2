
int FUN_1807389d0(longlong param_1,undefined8 param_2,ulonglong param_3,int param_4)

{
  int iVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 auStackX_8 [8];
  
  lVar3 = (longlong)param_4;
  lVar2 = 0;
  if (0 < param_4) {
    do {
      auStackX_8[lVar2] = (char)param_3;
      lVar2 = lVar2 + 1;
      param_3 = param_3 >> 8;
    } while (lVar2 < lVar3);
  }
  if ((param_3 != 0) && (0 < param_4)) {
    puVar4 = auStackX_8;
    for (; lVar3 != 0; lVar3 = lVar3 + -1) {
      *puVar4 = 0xff;
      puVar4 = puVar4 + 1;
    }
  }
  iVar1 = (**(code **)(param_1 + 0x10))(*(undefined8 *)(param_1 + 0x38),param_2,auStackX_8,param_4);
  return -(uint)(iVar1 != param_4);
}

