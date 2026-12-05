
void FUN_180155da0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  longlong lVar2;
  undefined *puVar3;
  undefined1 local_38 [8];
  undefined8 local_30;
  longlong local_28;
  undefined *local_20;
  
  iVar1 = *(int *)(param_2 + 0x10);
  lVar2 = (longlong)iVar1 * 0x10;
  if (*(longlong *)(param_1 + 8) == 0) {
    local_20 = (&PTR_s_trace_1802a6610)[(longlong)iVar1 * 2];
    if (local_20 == (undefined *)0x0) {
      return;
    }
    puVar3 = local_20 + *(longlong *)(&DAT_1802a6618 + lVar2);
    local_30 = param_4;
  }
  else {
    FUN_180158cf0(local_38,*(undefined8 *)(&DAT_1802a6618 + lVar2),(longlong *)(param_1 + 8),param_4
                  ,0xfffffffffffffffe);
    puVar3 = (&PTR_s_trace_1802a6610)[(longlong)iVar1 * 2];
    if (puVar3 != (undefined *)0x0) {
      FUN_180159fb0(param_4,puVar3,puVar3 + *(longlong *)(&DAT_1802a6618 + lVar2));
    }
    if (local_28 == 0) {
      return;
    }
    if (local_20 == (undefined *)0x0) {
      return;
    }
    puVar3 = local_20 + local_28;
  }
  FUN_180159fb0(local_30,local_20,puVar3);
  return;
}

