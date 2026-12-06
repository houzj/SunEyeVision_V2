
void FUN_18011b790(longlong param_1)

{
  size_t sVar1;
  ulonglong uVar2;
  code *pcVar3;
  undefined8 *_Dst;
  void *pvVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  longlong lVar8;
  ulonglong uVar9;
  
  uVar2 = *(ulonglong *)(param_1 + 0x10);
  uVar6 = 1;
  if (uVar2 != 0) {
    uVar6 = uVar2;
  }
  for (; (uVar6 == uVar2 || (uVar6 < 8)); uVar6 = uVar6 * 2) {
    if (0xfffffffffffffff - uVar6 < uVar6) {
      std::_Xlength_error("deque<T> too long");
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
  }
  uVar6 = uVar6 - uVar2;
  uVar2 = uVar2 + uVar6;
  _Dst = (undefined8 *)0x0;
  uVar9 = *(ulonglong *)(param_1 + 0x18) >> 2;
  if ((uVar2 != 0) &&
     ((0x1fffffffffffffff < uVar2 || (_Dst = operator_new(uVar2 * 8), _Dst == (undefined8 *)0x0))))
  {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  lVar8 = uVar9 * 8;
  pvVar4 = (void *)(lVar8 + *(longlong *)(param_1 + 8));
  sVar1 = ((*(longlong *)(param_1 + 0x10) * 8 - (longlong)pvVar4) + *(longlong *)(param_1 + 8) >> 3)
          * 8;
  pvVar4 = memmove(_Dst + uVar9,pvVar4,sVar1);
  pvVar4 = (void *)((longlong)pvVar4 + sVar1);
  if (uVar6 < uVar9) {
    memmove(pvVar4,*(void **)(param_1 + 8),uVar6 * 8);
    pvVar4 = (void *)(uVar6 * 8 + *(longlong *)(param_1 + 8));
    sVar1 = ((lVar8 - (longlong)pvVar4) + *(longlong *)(param_1 + 8) >> 3) * 8;
    pvVar4 = memmove(_Dst,pvVar4,sVar1);
    uVar9 = uVar6;
    puVar7 = (undefined8 *)((longlong)pvVar4 + sVar1);
  }
  else {
    sVar1 = (lVar8 >> 3) * 8;
    pvVar4 = memmove(pvVar4,*(void **)(param_1 + 8),sVar1);
    puVar5 = (undefined8 *)((longlong)pvVar4 + sVar1);
    lVar8 = uVar6 - uVar9;
    puVar7 = _Dst;
    if (lVar8 != 0) {
      for (; lVar8 != 0; lVar8 = lVar8 + -1) {
        *puVar5 = 0;
        puVar5 = puVar5 + 1;
      }
    }
  }
  if (uVar9 != 0) {
    for (; uVar9 != 0; uVar9 = uVar9 - 1) {
      *puVar7 = 0;
      puVar7 = puVar7 + 1;
    }
  }
  if (*(void **)(param_1 + 8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + uVar6;
  *(undefined8 **)(param_1 + 8) = _Dst;
  return;
}

