// rea decompile_all
// name: FUN_180007f30
// address: 0x180007f30
// body: available
// range: 0x180007f30-0x180008287 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180007f30(longlong param_1,undefined4 param_2,undefined8 *param_3)

{
  char *lpName;
  DWORD dwMaximumSizeHigh;
  char cVar1;
  DWORD DVar2;
  int iVar3;
  DWORD DVar4;
  longlong lVar5;
  undefined8 *puVar6;
  HANDLE pvVar7;
  LPVOID pvVar8;
  undefined8 uVar9;
  DWORD dwMaximumSizeLow;
  double dVar10;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar11;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar12;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  if (param_3 != (undefined8 *)0x0) {
    if (*(uint *)(param_3 + 2) != 0) {
      lpName = (char *)((longlong)param_3 + 0x14);
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (lpName[lVar5] != '\0');
      if (lVar5 != 0) {
        DVar4 = 0;
        dVar10 = (double)*(uint *)(param_3 + 2) * 1.1 + 128.0;
        lVar5 = 0;
        if ((9.223372036854776e+18 <= dVar10) &&
           (dVar10 = dVar10 - 9.223372036854776e+18, dVar10 < 9.223372036854776e+18)) {
          lVar5 = -0x8000000000000000;
        }
        lVar5 = (longlong)dVar10 + lVar5;
        dwMaximumSizeLow = (DWORD)lVar5;
        dwMaximumSizeHigh = (DWORD)((ulonglong)lVar5 >> 0x20);
        if (lVar5 == 0) {
          pvVar7 = (HANDLE)0x0;
        }
        else {
          pvVar7 = CreateFileMappingA((HANDLE)0xffffffffffffffff,(LPSECURITY_ATTRIBUTES)0x0,4,
                                      dwMaximumSizeHigh,dwMaximumSizeLow,lpName);
          DVar4 = GetLastError();
        }
        param_3[1] = pvVar7;
        *(DWORD *)(param_3 + 2) = dwMaximumSizeLow;
        if (DVar4 != 0) {
          uVar9 = 4;
          cVar1 = HSlog_ShouldLog();
          if (cVar1 != '\0') {
            puVar6 = FUN_180001320();
            if (0xf < (ulonglong)puVar6[3]) {
              puVar6 = (undefined8 *)*puVar6;
            }
            DVar2 = GetLastError();
            uVar9 = 4;
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] Create file mapping, name=%s, size=%llu, error=%d"
                           ,puVar6,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x124,lpName
                           ,lVar5,DVar2);
          }
          FUN_180008290(uVar9,param_2,param_3);
          iVar3 = FUN_1800084f0(param_1,lpName);
          if (iVar3 == 0) {
            if (lVar5 == 0) {
              pvVar7 = (HANDLE)0x0;
            }
            else {
              pvVar7 = CreateFileMappingA((HANDLE)0xffffffffffffffff,(LPSECURITY_ATTRIBUTES)0x0,4,
                                          dwMaximumSizeHigh,dwMaximumSizeLow,lpName);
              DVar4 = GetLastError();
            }
            param_3[1] = pvVar7;
            *(DWORD *)(param_3 + 2) = dwMaximumSizeLow;
            if (DVar4 == 0) goto LAB_18000814d;
            uVar9 = 4;
            cVar1 = HSlog_ShouldLog();
            if (cVar1 != '\0') {
              puVar6 = FUN_180001320();
              if (0xf < (ulonglong)puVar6[3]) {
                puVar6 = (undefined8 *)*puVar6;
              }
              DVar4 = GetLastError();
              uVar9 = 4;
              HSlog_LogPrint(4,
                             "[%s] [ModuId:%d] [%s@%d] Create file mapping, name=%s, size=%llu, error=%d"
                             ,puVar6,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x130,
                             lpName,lVar5,DVar4);
            }
            FUN_180008290(uVar9,param_2,param_3);
          }
          return 0xe0000015;
        }
LAB_18000814d:
        pvVar8 = MapViewOfFile((HANDLE)param_3[1],0xf001f,0,0,0);
        *param_3 = pvVar8;
        if (pvVar8 == (LPVOID)0x0) {
          uVar9 = 4;
          cVar1 = HSlog_ShouldLog();
          if (cVar1 != '\0') {
            puVar6 = FUN_180001320();
            if (0xf < (ulonglong)puVar6[3]) {
              puVar6 = (undefined8 *)*puVar6;
            }
            DVar4 = GetLastError();
            uVar9 = 4;
            HSlog_LogPrint(4,
                           "[%s] [ModuId:%d] [%s@%d] Map view of file failed, name=%s, sys error=%d"
                           ,puVar6,param_2,"CModuleSharedMemoryBase::CreateOpenMapping",0x13a,lpName
                           ,DVar4);
          }
          FUN_180008290(uVar9,param_2,param_3);
          return 0xe0000015;
        }
        return 0;
      }
    }
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar6 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar6 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CreateOpenMapping fail,size=%d, len=%d",puVar6,
                     param_2,"CModuleSharedMemoryBase::CreateOpenMapping",CONCAT44(uVar11,0x119),
                     CONCAT44(uVar12,*(undefined4 *)(param_3 + 2)),(longlong)param_3 + 0x14);
    }
  }
  return 0xe0000001;
}

