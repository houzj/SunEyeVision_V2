// rea decompile_all
// name: FUN_18002a520
// address: 0x18002a520
// body: available
// range: 0x18002a520-0x18002a6ff inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002a520(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  _FILETIME local_38;
  _FILETIME local_30;
  
  GetSystemTimeAsFileTime(&local_38);
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  lVar3 = (longlong)local_38 / 10;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  plVar5 = (longlong *)**(longlong **)(param_1 + 0x30);
  if (plVar5 != *(longlong **)(param_1 + 0x30)) {
    do {
      if (plVar5[9] == 0) {
        GetSystemTimeAsFileTime(&local_38);
        plVar5[9] = (longlong)local_38 / 10 + -0x295e9648864000;
      }
      else if ((longlong)(int)plVar5[8] <= ((lVar3 + -0x295e9648864000) - plVar5[9]) / 1000) {
        GetSystemTimeAsFileTime(&local_30);
        plVar5[9] = (longlong)local_30 / 10 + -0x295e9648864000;
        if ((code *)plVar5[6] != (code *)0x0) {
          (*(code *)plVar5[6])((int)plVar5[5],plVar5[7]);
        }
      }
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plVar5 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar5 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar1 = *(char *)(plVar5[1] + 0x19);
          plVar4 = (longlong *)plVar5[1];
          plVar2 = plVar5;
          while ((plVar5 = plVar4, cVar1 == '\0' && (plVar2 == (longlong *)plVar5[2]))) {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar4 = (longlong *)plVar5[1];
            plVar2 = plVar5;
          }
        }
      }
    } while (plVar5 != *(longlong **)(param_1 + 0x30));
  }
  if (lpCriticalSection == (LPCRITICAL_SECTION)0x0) {
    return;
  }
                    /* WARNING: Could not recover jumptable at 0x00018002a6f3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  LeaveCriticalSection(lpCriticalSection);
  return;
}

