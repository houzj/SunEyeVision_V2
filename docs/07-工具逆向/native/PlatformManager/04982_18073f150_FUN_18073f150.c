
void FUN_18073f150(longlong param_1,undefined8 param_2,int param_3,ushort param_4)

{
  char cVar1;
  int iVar2;
  byte bVar3;
  
  iVar2 = *(int *)(param_1 + 0x1714);
  if (iVar2 < 0xe) {
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | param_4 << ((byte)iVar2 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar2 + 3;
  }
  else {
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | param_4 << ((byte)iVar2 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar1 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xd;
    *(ushort *)(param_1 + 0x1710) = param_4 >> (0x10U - cVar1 & 0x1f);
  }
  func_0x00018073f2f0(param_1);
  *(byte *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) = (byte)param_3;
  *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
  bVar3 = (byte)((uint)param_3 >> 8);
  *(byte *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) = bVar3;
  *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
  *(byte *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) = ~(byte)param_3;
  *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
  *(byte *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) = ~bVar3;
  *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
  func_0x000180746604((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10),param_2,
                      param_3);
  *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + param_3;
  return;
}

