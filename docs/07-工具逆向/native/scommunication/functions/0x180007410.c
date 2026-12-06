// rea decompile_all
// name: CHKR_CommunicationHkrmq::HKR_GetLastErrorMsg
// address: 0x180007410
// body: available
// range: 0x180007410-0x180007412 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual char const * __ptr64 __cdecl CHKR_CommunicationHkrmq::HKR_GetLastErrorMsg(int)
   __ptr64 */

char * __thiscall
CHKR_CommunicationHkrmq::HKR_GetLastErrorMsg(CHKR_CommunicationHkrmq *this,int param_1)

{
                    /* 0x7410  246  ?HKR_GetLastErrorMsg@CHKR_CommunicationHkrmq@@UEAAPEBDH@Z
                       0x7410  248  ?HKR_GetLastErrorMsg@CHKR_CommunicationPCIEMq@@UEAAPEBDH@Z
                       0x7410  251
                       ?HKR_GetOption@CHKR_CommunicationHkrmq@@UEAAHQEAUHKR_COMM_OPTION_INFO__@@@Z
                       0x7410  253
                       ?HKR_GetOption@CHKR_CommunicationPCIEMq@@UEAAHQEAUHKR_COMM_OPTION_INFO__@@@Z
                       0x7410  254
                       ?HKR_GetOption@CHKR_CommunicationUdp@@UEAAHQEAUHKR_COMM_OPTION_INFO__@@@Z
                       0x7410  259
                       ?HKR_GetOptionList@CHKR_CommunicationUdp@@UEAAHQEAUHKR_COMM_OPTION_INFO_LIST__@@@Z
                       0x7410  269
                       ?HKR_Init@CHKR_CommunicationUdp@@UEAAHQEBUHKR_COMM_INIT_INFO__@@@Z
                       0x7410  274
                       ?HKR_Read@CHKR_CommunicationUdp@@UEAAHQEAUHKR_COMM_READ_INFO__@@@Z
                       0x7410  279
                       ?HKR_SetOption@CHKR_CommunicationUdp@@UEAAHQEBUHKR_COMM_OPTION_INFO__@@@Z
                       0x7410  284
                       ?HKR_SetOptionList@CHKR_CommunicationUdp@@UEAAHQEBUHKR_COMM_OPTION_INFO_LIST__@@@Z
                       0x7410  289
                       ?HKR_Write@CHKR_CommunicationUdp@@UEAAHQEBUHKR_COMM_WRITE_INFO__@@@Z */
  return (char *)0x0;
}

