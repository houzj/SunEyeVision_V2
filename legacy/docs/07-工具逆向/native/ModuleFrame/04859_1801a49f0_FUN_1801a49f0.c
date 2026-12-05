
longlong FUN_1801a49f0(longlong *param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong *plVar5;
  
  uVar4 = param_3 + 7U & 0xfffffffffffffff8;
  if ((param_1[6] != 0) && ((code *)param_1[0x10] != (code *)0x0)) {
    (*(code *)param_1[0x10])(param_2,uVar4);
  }
  lVar3 = *(longlong *)((longlong)ThreadLocalStoragePointer + (ulonglong)_tls_index * 8);
  plVar5 = (longlong *)(lVar3 + 8);
  if ((*plVar5 == *param_1) && (lVar3 = *(longlong *)(lVar3 + 0x10), lVar3 != 0)) {
    if (uVar4 <= (ulonglong)(*(longlong *)(lVar3 + 0x18) - *(longlong *)(lVar3 + 0x10))) {
      lVar1 = *(longlong *)(lVar3 + 0x10);
      *(ulonglong *)(lVar3 + 0x10) = lVar1 + uVar4;
      return lVar1 + lVar3;
    }
  }
  else {
    puVar2 = (undefined8 *)param_1[2];
    if ((puVar2 != (undefined8 *)0x0) &&
       (((longlong *)*puVar2 == plVar5 &&
        (lVar3 = puVar2[2], uVar4 <= (ulonglong)(puVar2[3] - lVar3))))) {
      puVar2[2] = lVar3 + uVar4;
      return lVar3 + (longlong)puVar2;
    }
  }
  lVar3 = FUN_1801a4ad0(param_1,uVar4);
  return lVar3;
}

