
void FUN_1800f3cd0(longlong param_1)

{
  size_t sVar1;
  ulonglong uVar2;
  code *pcVar3;
  undefined8 *_Dst;
  void *pvVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  
  uVar2 = *(ulonglong *)(param_1 + 0x10);
  uVar7 = 1;
  if (uVar2 != 0) {
    uVar7 = uVar2;
  }
  for (; (uVar7 == uVar2 || (uVar7 < 8)); uVar7 = uVar7 * 2) {
    if (0x7ffffffffffffff - uVar7 < uVar7) {
      std::_Xlength_error("deque<T> too long");
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
  }
  uVar7 = uVar7 - uVar2;
  _Dst = (undefined8 *)0x0;
  uVar2 = uVar2 + uVar7;
  uVar6 = *(ulonglong *)(param_1 + 0x18);
  if ((uVar2 != 0) &&
     ((0x1fffffffffffffff < uVar2 || (_Dst = operator_new(uVar2 * 8), _Dst == (undefined8 *)0x0))))
  {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  lVar9 = uVar6 * 8;
  pvVar4 = (void *)(lVar9 + *(longlong *)(param_1 + 8));
  sVar1 = ((*(longlong *)(param_1 + 0x10) * 8 - (longlong)pvVar4) + *(longlong *)(param_1 + 8) >> 3)
          * 8;
  pvVar4 = memmove(_Dst + uVar6,pvVar4,sVar1);
  pvVar4 = (void *)((longlong)pvVar4 + sVar1);
  if (uVar7 < uVar6) {
    memmove(pvVar4,*(void **)(param_1 + 8),uVar7 * 8);
    pvVar4 = (void *)(uVar7 * 8 + *(longlong *)(param_1 + 8));
    sVar1 = ((lVar9 - (longlong)pvVar4) + *(longlong *)(param_1 + 8) >> 3) * 8;
    pvVar4 = memmove(_Dst,pvVar4,sVar1);
    uVar6 = uVar7;
    puVar8 = (undefined8 *)((longlong)pvVar4 + sVar1);
  }
  else {
    sVar1 = (lVar9 >> 3) * 8;
    pvVar4 = memmove(pvVar4,*(void **)(param_1 + 8),sVar1);
    puVar5 = (undefined8 *)((longlong)pvVar4 + sVar1);
    lVar9 = uVar7 - uVar6;
    puVar8 = _Dst;
    if (lVar9 != 0) {
      for (; lVar9 != 0; lVar9 = lVar9 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
    }
  }
  if (uVar6 != 0) {
    for (; uVar6 != 0; uVar6 = uVar6 - 1) {
      *puVar8 = 0;
      puVar8 = puVar8 + 1;
    }
  }
  if (*(void **)(param_1 + 8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + uVar7;
  *(undefined8 **)(param_1 + 8) = _Dst;
  return;
}

