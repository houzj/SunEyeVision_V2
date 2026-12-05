
undefined8 FUN_1806a3820(longlong param_1,int param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  code *pcVar4;
  longlong lVar5;
  undefined8 uVar6;
  
  lVar1 = param_1 + 0x238;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar2 = *(undefined8 **)(param_1 + 0x228);
  for (puVar3 = (undefined8 *)*puVar2; puVar3 != puVar2; puVar3 = (undefined8 *)*puVar3) {
    if (param_2 == *(int *)(puVar3 + 2)) goto code_r0x0001806a38ce;
  }
  lVar5 = FUN_1805a2b50();
  if (*(longlong *)(param_1 + 0x230) == 0xaaaaaaaaaaaaaa9) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar4 = (code *)swi(3);
    uVar6 = (*pcVar4)();
    return uVar6;
  }
  *(longlong *)(param_1 + 0x230) = *(longlong *)(param_1 + 0x230) + 1;
  puVar2[1] = lVar5;
  **(longlong **)(lVar5 + 8) = lVar5;
code_r0x0001806a38ce:
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return 0;
}

