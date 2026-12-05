
void FUN_1806fe590(longlong param_1,ulonglong param_2)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lStack_68;
  undefined8 uStack_60;
  longlong lStack_58;
  ulonglong uStack_50;
  longlong lStack_48;
  undefined8 uStack_40;
  longlong lStack_38;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_50 = uStack_50 & 0xffffffff00000000;
  if (*(longlong *)(param_1 + 0x28) == 0) {
    lVar4 = malloc(0x18);
  }
  else {
    lVar4 = FUN_1806f8e70(*(longlong *)(param_1 + 0x28),0x18);
  }
  lStack_58 = *(longlong *)(param_1 + 0x28);
  lStack_68 = 0;
  uStack_60 = 0;
  uStack_50 = lVar4;
  lStack_68 = FUN_1806fe6f0(&lStack_68);
  lStack_38 = lVar4;
  if (lVar4 != 0) {
    lStack_48 = lStack_58;
    FUN_1806f9a90(lVar4,&lStack_68,&lStack_48);
  }
  cVar1 = *(char *)((longlong)*(longlong **)(lStack_68 + 8) + 0x19);
  plVar3 = *(longlong **)(lStack_68 + 8);
  while (cVar1 == '\0') {
    FUN_1806fe990(&lStack_68,plVar3[2]);
    plVar2 = (longlong *)*plVar3;
    if (lStack_58 == 0) {
      free(plVar3);
    }
    plVar3 = plVar2;
    cVar1 = *(char *)((longlong)plVar2 + 0x19);
  }
  *(longlong *)(lStack_68 + 8) = lStack_68;
  *(longlong *)lStack_68 = lStack_68;
  *(longlong *)(lStack_68 + 0x10) = lStack_68;
  uStack_60 = 0;
  if (lStack_58 == 0) {
    free(lStack_68);
  }
  FUN_1806faa90(param_1,param_2 ^ 1,lVar4);
  FUN_1806faa90(param_1,param_2,lVar4);
  *(longlong *)(*(longlong *)(param_1 + 0x20) + (param_2 ^ 1) * 8) = lVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x20) + param_2 * 8) = lVar4;
  return;
}

