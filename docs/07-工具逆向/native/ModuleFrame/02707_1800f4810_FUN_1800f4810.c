
void FUN_1800f4810(undefined8 *param_1)

{
  char cVar1;
  BOOL BVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,1,
                  "[%s@%d] CImageMappingInfo destroyed, name=%s, handle=%llx, view=%llx, , size=%d",
                  "CImageMappingInfo::~CImageMappingInfo",0x23,puVar4,param_1[4],param_1[6],
                  param_1[5]);
  }
  if (((LPCVOID)param_1[6] != (LPCVOID)0x0) &&
     (BVar2 = UnmapViewOfFile((LPCVOID)param_1[6]), BVar2 == 0)) {
    GetLastError();
  }
  if (((HANDLE)param_1[4] != (HANDLE)0x0) && (BVar2 = CloseHandle((HANDLE)param_1[4]), BVar2 == 0))
  {
    GetLastError();
  }
  if (0xf < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return;
}

