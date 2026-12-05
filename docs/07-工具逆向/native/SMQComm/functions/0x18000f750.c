// rea decompile_all
// name: FUN_18000f750
// address: 0x18000f750
// body: available
// range: 0x18000f750-0x18000f978 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18000f750(longlong *param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong *plVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong *plVar5;
  longlong *plVar6;
  
  if ((char)param_1[0x21] == '\0') {
    SetEvent((HANDLE)param_1[0x38]);
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      plVar6 = param_1 + 0x22;
      if (0xf < (ulonglong)param_1[0x25]) {
        plVar6 = (longlong *)*plVar6;
      }
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,2,"[%s@%d] [Subject] exit reconnect to server[%s]",
                    "CMQCommSubject::ProcessReconnect",0x96,plVar6);
    }
    return 0;
  }
  ResetEvent((HANDLE)param_1[0x38]);
  plVar6 = param_1 + 0x22;
  plVar5 = plVar6;
  if (0xf < (ulonglong)param_1[0x25]) {
    plVar5 = (longlong *)*plVar6;
  }
  iVar3 = (**(code **)(*param_1 + 0x90))(param_1,plVar5,1,5,1);
  if (iVar3 == 0) {
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      if (0xf < (ulonglong)param_1[0x25]) {
        plVar6 = (longlong *)*plVar6;
      }
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,2,"[%s@%d] reconnect to server[%s] succ!!!",
                    "CMQCommSubject::ProcessReconnect",0xa2,plVar6);
    }
    lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x39);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    plVar6 = *(longlong **)param_1[0x3e];
    if (plVar6 != (longlong *)param_1[0x3e]) {
      do {
        if ((ulonglong)plVar6[7] < 0x10) {
          plVar5 = plVar6 + 4;
        }
        else {
          plVar5 = (longlong *)plVar6[4];
        }
        iVar3 = (**(code **)(*param_1 + 0x50))(param_1,plVar5,(int)plVar6[8]);
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar6[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar2 = *(char *)(*plVar5 + 0x19);
            plVar6 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar2 == '\0') {
              cVar2 = *(char *)(*plVar5 + 0x19);
              plVar6 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar2 = *(char *)(plVar6[1] + 0x19);
            plVar1 = (longlong *)plVar6[1];
            plVar5 = plVar6;
            while ((plVar6 = plVar1, cVar2 == '\0' && (plVar5 == (longlong *)plVar6[2]))) {
              cVar2 = *(char *)(plVar6[1] + 0x19);
              plVar1 = (longlong *)plVar6[1];
              plVar5 = plVar6;
            }
          }
        }
      } while (plVar6 != (longlong *)param_1[0x3e]);
    }
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    SetEvent((HANDLE)param_1[0x38]);
  }
  else {
    cVar2 = FUN_180002bf0(3);
    if (cVar2 != '\0') {
      if (0xf < (ulonglong)param_1[0x25]) {
        plVar6 = (longlong *)*plVar6;
      }
      uVar4 = FUN_180002910();
      FUN_180002af0(uVar4,3,"[%s@%d] reconnect to server[%s] failed!!!",
                    "CMQCommSubject::ProcessReconnect",0x9f,plVar6);
      return iVar3;
    }
  }
  return iVar3;
}

