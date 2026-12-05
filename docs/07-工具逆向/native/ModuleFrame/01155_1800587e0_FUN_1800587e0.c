
uint FUN_1800587e0(undefined8 param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  uint in_EAX;
  DWORD DVar2;
  
  if (*(LPCVOID *)(param_2 + 10) != (LPCVOID)0x0) {
    in_EAX = UnmapViewOfFile(*(LPCVOID *)(param_2 + 10));
    if (in_EAX == 0) {
      DVar2 = GetLastError();
      in_EAX = 0;
      if (DVar2 != 0) {
        in_EAX = FUN_18001dbc0(4);
        if ((char)in_EAX != '\0') {
          uVar1 = FUN_18001db50();
          in_EAX = FUN_180015b40(uVar1,4,"[%s@%d] Unmap view of file failed, sys error=%d",
                                 "CControlDelegate::ReleaseSharedMemory",0x1276,DVar2);
        }
      }
    }
    *(undefined8 *)(param_2 + 10) = 0;
  }
  if (*(HANDLE *)(param_2 + 8) != (HANDLE)0x0) {
    in_EAX = CloseHandle(*(HANDLE *)(param_2 + 8));
    if (in_EAX == 0) {
      DVar2 = GetLastError();
      in_EAX = 0;
      if (DVar2 != 0) {
        in_EAX = FUN_18001dbc0(4);
        if ((char)in_EAX != '\0') {
          uVar1 = FUN_18001db50();
          in_EAX = FUN_180015b40(uVar1,4,"[%s@%d] Close file mapping failed, sys error=%d",
                                 "CControlDelegate::ReleaseSharedMemory",0x127f,DVar2);
        }
      }
    }
    *(undefined8 *)(param_2 + 8) = 0;
  }
  *param_2 = 0;
  return in_EAX & 0xffffff00;
}

