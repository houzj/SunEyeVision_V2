
ulonglong FUN_18002dbb0(longlong param_1)

{
  void *pvVar1;
  int iVar2;
  ulonglong in_RAX;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  __uint64 _Var10;
  wchar_t *_Dest;
  ulonglong uVar11;
  longlong *plVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 local_res8 [8];
  void *local_40;
  longlong lStack_38;
  undefined8 local_30;
  
  if (*(longlong *)(param_1 + 0xe0) == 0) {
    uVar11 = in_RAX & 0xffffffffffffff00;
  }
  else {
    FUN_18002ee90();
    FUN_18002e630(param_1);
    FUN_18002e7c0(param_1);
    lVar3 = FUN_1800277e0(param_1 + 1000);
    lVar14 = 0;
    for (lVar13 = (*(longlong *)(param_1 + 0x678) - *(longlong *)(param_1 + 0x670)) / 0x220;
        lVar13 != 0; lVar13 = lVar13 + -1) {
      plVar12 = (longlong *)(*(longlong *)(param_1 + 0x670) + lVar14);
      lVar4 = (**(code **)(*plVar12 + 0x20))(plVar12);
      lVar5 = (**(code **)(plVar12[0xc] + 0x20))();
      lVar6 = (**(code **)(plVar12[0x1d] + 0x20))();
      lVar7 = FUN_18002d150(plVar12 + 0x2a);
      lVar8 = (**(code **)(plVar12[0x2d] + 0x20))();
      lVar9 = (**(code **)(plVar12[0x3a] + 0x20))();
      lVar3 = lVar3 + lVar4 + lVar5 + lVar6 + lVar7 + lVar8 + lVar9;
      lVar14 = lVar14 + 0x220;
    }
    local_res8[0] = 0;
    local_40 = (void *)0x0;
    lStack_38 = 0;
    local_30 = 0;
    FUN_180034900(&local_40,lVar3,local_res8);
    pvVar1 = local_40;
    FUN_18002e590(param_1,local_40);
    lVar13 = lStack_38 - (longlong)pvVar1;
    _Var10 = SUB168(ZEXT816(2) * ZEXT816(9),0);
    if (SUB168(ZEXT816(2) * ZEXT816(9),8) != 0) {
      _Var10 = 0xffffffffffffffff;
    }
    _Dest = operator_new(_Var10);
    mbstowcs(_Dest,"Workbook",8);
    _Dest[8] = L'\0';
    iVar2 = FUN_180022c10(param_1,_Dest,pvVar1,lVar13);
    operator_delete__(_Dest);
    if (pvVar1 != (void *)0x0) {
      operator_delete(pvVar1);
    }
    uVar11 = (ulonglong)(iVar2 == 1);
  }
  return uVar11;
}

